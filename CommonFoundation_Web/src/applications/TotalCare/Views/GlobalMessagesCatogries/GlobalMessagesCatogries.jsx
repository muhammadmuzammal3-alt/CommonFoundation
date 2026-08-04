import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { Col, Container, Row } from "reactstrap";
import TreeView from "./TreeStructure/TreeView";
import { GENERIC_CRUD } from "../../../../system";
import { allSharedComponents } from "../../../../shared";
import { globalMessagesCategoriesConstants } from "../../Constants";
import { globalMessagesCategoriesActions } from "../../Redux/Actions";

//You can extract any shared component needed from here.
const { ScreenTitle } = allSharedComponents;

const { COMPONENT_NAME } = globalMessagesCategoriesConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

const GlobalMesagesCatogries = (props) => {
  const [tree, setTree] = useState([...props.treeData]);

  //Get the updated tree from server.
  useEffect(() => {
    props.getTreeData();
    //eslint-disable-next-line
  }, []);

  //Set the updated tree from server into our local component state.
  useEffect(() => {
    setTree([...props.treeData]);
    //eslint-disable-next-line
  }, [props.treeData]);

  return (
    <Container>
      <Row>
        <Col>
          <ScreenTitle
            type={RETRIEVE_All}
            componentName={COMPONENT_NAME}
            componentTitle={"global_categories"}
          />
        </Col>
      </Row>
      <Row>
        <Col className="p-0">
          <TreeView tree={tree} setTree={setTree} rtl={props.rtl}/>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  treeData: state.globalMessagesCategories.treeData,
  rtl: state.rtl.direction,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  getTreeData: () => dispatch(globalMessagesCategoriesActions.getTreeData()),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(GlobalMesagesCatogries);
