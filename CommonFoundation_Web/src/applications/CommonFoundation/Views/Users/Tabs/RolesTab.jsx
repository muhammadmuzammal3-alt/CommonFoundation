import React, { useEffect } from "react";
import Select from "react-select";
import { Label } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import Protect from "../../../../../shared/components/RBAC-HOC/Wrapper";

const RolesTab = (props) => {
  const { t } = useTranslation("common");

  useEffect(() => {
    props.setselectedRoles(props.userRoles);
    //eslint-disable-next-line
  }, [props.userRoles]);

  return (
    <div>
      <div className="roles-tab pt-3 ">
        <div className="h-20rem">
          <div className="row ">
            <div className="col-12 multi-select-height px-1">
              <Label>{t("roles")}</Label>
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_roles"
              >
                <Select
                  isDisabled={props.model.disabled}
                  maxMenuHeight={250}
                  isMulti
                  name="colors"
                  options={props.allRoles}
                  value={props.selectedRoles}
                  getOptionLabel={(x) => x.roleDescription}
                  getOptionValue={(x) => x.id}
                  className="basic-multi-select"
                  classNamePrefix="custom-select"
                  onChange={props.setselectedRoles}
                  placeholder={t("select_roles")}
                />
              </Protect>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    allRoles: state.role.allRoles,
    userRoles: state.user.roles,
  };
};

// mapping actions via props
export default connect(mapStateToProps)(RolesTab);
