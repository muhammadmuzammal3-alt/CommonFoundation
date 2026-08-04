import React from "react";
import classNames from "classnames";
import { useTranslation } from "react-i18next";
import { Button, ButtonToolbar, Modal } from "reactstrap";

const AlertModal = (props) => {
  const { t } = useTranslation("common");

  const modalClass = classNames({
    "modal-dialog--colored": false,
    "modal-dialog--header": false,
  });

  return (
    <div>
      <Modal
        isOpen={props.modal}
        toggle={props.toggle}
        modalClassName="ltr-support"
        className={`modal-dialog--danger ${modalClass}`}
        size="sm"
        backdrop="static"
      >
        <div className="modal__header">
          <button
            className="lnr lnr-cross modal__close-btn"
            type="button"
            onClick={() => {
              props.toggle();
            }}
          />
          <span className="lnr lnr-cross-circle modal__title-icon" />
          <h4 className="text-modal  modal__title">{t("stop!")}</h4>
        </div>
        <div className="modal__body">{props.message}</div>
        <ButtonToolbar className="modal__footer">
          <Button
            className="modal_cancel"
            onClick={() => {
              props.toggle();
            }}
          >
            {t("cancel")}
          </Button>{" "}
          <Button
            className="modal_ok"
            outline={false}
            color="danger"
            onClick={() => {
              props.function();
            }}
          >
            {t("ok")}
          </Button>
        </ButtonToolbar>
      </Modal>
    </div>
  );
};

export default AlertModal;
